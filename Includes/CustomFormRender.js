var formBuilder = "";

function  formConfigure(formConfigData){

    var fbTemplate = document.getElementById('fb-editor');
  
    let fields = [
        {
            label: 'Time',
            type: 'time',
            className: 'form-control',
            icon: '🕒'

        },
        {
            label: "Dropdown",
            type: "select",
            className: 'form-control',
            multiple: "false",
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Radio Button",
            type: "radio-group",
            className: 'form-control',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Checkbox",
            type: "checkbox-group",
            className: 'form-control',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Currency",
            type: "Currency",
            className: 'form-control',
            icon: '<i class="fa fa-money"></i>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Lead Source",
            type: "Source",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">LS</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Vertical",
            type: "Vertical",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">V</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "Country",
            type: "Country",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">C</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "State",
            type: "State",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">CS</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "City",
            type: "City",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">CC</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
        {
            label: "User List",
            type: "UserList",
            className: 'form-control',
            icon: '<span style="font-weight: bold;font-family: cursive;">UL</span>',
            values: [{
                label: '',
                value: ''
            }]
        },
    ];
    var templates = {

        time: function (fieldData) {
            return {
                field: '<input type="time" class="form-control"/>',
                onRender: function () {
                   
                }
            };
        },

        Currency: function (fieldData) {
            return {
                field: '<input type="text" class="form-control"/>',
                onRender: function () {

                }
            };
        },

        Source: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="Lead Sources List" disabled/>',
                onRender: function () {

                }
            };
        },

        Vertical: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="Verticals List" disabled/>',
                onRender: function () {

                }
            };
        },
        Country: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="Country List" disabled/>',
                onRender: function () {

                }
            };
        },
        State: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="State List" disabled/>',
                onRender: function () {

                }
            };
        },
        City: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="City List" disabled/>',
                onRender: function () {

                }
            };
        },
        UserList: function (fieldData) {
            return {
                field: '<input type="text" class="form-control" placeholder="User List" disabled/>',
                onRender: function () {

                }
            };
        },
    }
    var fbOptions = {
        stickyControls: {
            enable: false
        },
        sortableControls: true,
        fields: fields,
        disabledActionButtons: ['data'],
        templates: templates,
        disabledAttrs: ['access', 'inline', 'toggle', 'other', 'className', 'type', 'name', 'placeholder', 'step', 'maxlength', 'type', 'minlength', 'min', 'max', 'subtype', 'value', 'rows', 'Modeldescription'],
        disableFields: ['hidden', 'button', 'file', 'select', 'radio-group', 'checkbox-group'],
        editOnAdd: true,
    };
    formBuilder = $(fbTemplate).formBuilder(fbOptions);



    setTimeout(function () {

        formBuilder.actions.setData(formConfigData);
    }, 1000);

}


function saveFormJson(url, Btn)
{
    var res = true;
    var id = $("#hdnFormId").val();

    var name = $("#FormName").val();

    var form_json = formBuilder.actions.getData('json');

    if (name == "") {
        $("#FormName").parent().find('.has-error').html('Required*');
        res = false;
    }

    if (form_json == "[]" || form_json == undefined) {
       
        $("#fb-editor .form-wrap").append(' <label class="has-error error-form">&nbsp;&nbsp;Please add atleast one field.</label>');
        res = false;
    }
    else {
        var objFormData = JSON.parse(form_json);

        objFormData.forEach(function (item) {
            if (item.label) {
                var div = document.createElement("div");
                div.innerHTML = item.label;
                var text = div.innerText;
                item.label = text;
            }
        });

        var valueArr = objFormData.map(function (item) { return item.label });

        var isDuplicate = valueArr.some(function (item, idx) {
            return valueArr.indexOf(item) != idx
        });
        if (isDuplicate) {
            $("#fb-editor .form-wrap").append(' <label class="has-error error-form">&nbsp;&nbsp;Two fields cannot have same label</label>');

            res = false;
        }

        valueArr.forEach(function (item) {

            if (item.length > 1000) {
                $("#fb-editor .form-wrap").append(' <label class="has-error error-form">&nbsp;&nbsp;Label text can not be more then 1000 characters</label>');
      
                res = false;
                return;
            }
        })

        form_json = JSON.stringify(objFormData)
    }

    if (res == true) {
        $(Btn).attr("data-loading", "");
        var data = {
            FormName: name,
            FormJson: form_json,
            FormID: id
        };
    
        $.ajax({
            url: url,
            type: "post",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(data),
            dataType: "json",
            success: function (result) {
                if (result.Status == true) {

                    toastr["success"](result.Message);
                    $("#hdnFormId").val(result.ID);
                }
                else {
                    toastr["error"](result.Message);
                }
                $(Btn).removeAttr("data-loading");
            },
            error: function (xhr) {
                if (xhr.status === 401) {
                    window.location.reload();
                    return;
                }
                toastr["error"]("Something went wrong. Please try after some time.");
                $(Btn).removeAttr("data-loading");
            }
        });
    }
}

var form_json = [];
var formData = [];
function renderFormFields(result, form)
{
    form_json = JSON.parse(result.FormJson);
    console.log(form_json);
    $(form).html('');
    for (var i = 0; i < form_json.length; i++) {
        var type = form_json[i].type;
        var label = form_json[i].label;
        var regex = /(<([^>]+)>)/ig;
        label = label.replace(regex, "").replaceAll("&nbsp;", "").trim();
        var required = form_json[i].required != undefined ? form_json[i].required : false;
        var item = '';
        var name = label.trim().split(' ').join('_');
        if (type == "textarea") {
            item = '<textarea class="form-control" placeholder="" name=' + name + ' data-required="' + required + '" rows="4"></textarea>';
        }
        else if (type == "autocomplete") {
            console.log(label)
            var values = form_json[i].values;
            var autocompleteSource = [];
            for (var j = 0; j < values.length; j++) {
                autocompleteSource.push(values[j].label);
            }
            item = '<input type="text" class="form-control autocompleteField" placeholder="" name=' + name + ' data-required="' + required + '" data-autocomplete= "' + autocompleteSource.join() + '"/>';
        }
        else if (type == "date") {
           
            item = '<input type="date" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '"/>';
        }
        else if (type == "time") {
            item = '<input type="time" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '"/>';
        }
        else if (type == "header") {
            item = '<h5>' + label + '</h5><hr>';

        }
        else if (type == "paragraph") {
            item = '<p>' + label + '</p>';

        }

        else if (type == "number") {
            item = '<input type="number" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '"/>';
        }
        else if (type == "text") {
            item = '<input type="text" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '"/>';
        }
        else if (type == "file") {
            var multiple = form_json[i].multiple != undefined ? form_json[i].multiple : false;
            item = '<input type="file" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '" multiple = "' + multiple + '"/>';
        }
        else if (type == "radio-group") {
            var values = form_json[i].values;
            for (var j = 0; j < values.length; j++) {
                item += '<div class="radio" style="margin:0"><input type="radio" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '" value="' + values[j].label + '" style="width:fit-content;margin-left: 3px;margin-top:0"/> <label style="margin-top: 6px;">' + values[j].label + '</label/></div>';

            }

            item = '<div class="radio-group">' + item + '  </div>'
        }
        else if (type == "checkbox-group") {
            var values = form_json[i].values;
            for (var j = 0; j < values.length; j++) {
                item += '<div class="radio" style="margin:0"><input type="checkbox" class="form-control" placeholder="" name=' + name + ' data-required="' + required + '" value="' + values[j].label + '" style="width:fit-content;margin-left: 3px;margin-top:0;position : absolute"/> <label style="margin-top: 6px;">' + values[j].label + '</label/></div>';

            }

            item = '<div class="radio-group">' + item + '  </div>'
        }
        else if (type == "select") {
            var values = form_json[i].values;
            var multiple = form_json[i].multiple != undefined ? form_json[i].multiple : false;
            if (multiple == false) {
                item += '<option  value="">select</option>';
            }
            for (var j = 0; j < values.length; j++) {
                var selected = values[j].selected === true ? ' selected' : '';
                item += '<option value="' + values[j].label + '"' + selected + '>' + values[j].label + '</option>';
               // item += '<option  value="' + values[j].label + '">' + values[j].label + '</option>';

            }
            if (multiple == true) {
                item = '<select class="form-control customSelect" name=' + name + ' data-required="' + required + ' " multiple>' + item + '  </select>'
            }
            else {
                item = '<select class="form-control customSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            }
        }
        else if (type == "Currency") {
            item = '<select class="form-control customSelect currencySelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetCurrencyList", type);
        }
        else if (type == "Source") {
            item = '<select class="form-control customSelect sourceSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetDropDownValues?CategoryID=7", type);
        }
        else if (type == "Vertical") {
            item = '<select class="form-control customSelect verticalSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetDropDownValues?CategoryID=4", type);
        }
        else if (type == "Country") {
            item = '<select class="form-control customSelect countrySelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetCountryList", type);
        }
        else if (type == "State") {
            item = '<select class="form-control customSelect stateSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetStateList?CountryID=0", type);
        }
        else if (type == "City") {
            item = '<select class="form-control citySelect customSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetCityList?StateID=0", type);
        }
        else if (type == "UserList") {
            item = '<select class="form-control customSelect userlistSelect" name=' + name + ' data-required="' + required + ' " >' + item + '  </select>'
            getDropDownValues(label, "/settings/GetReportingManagerList", type);
        }

        if (item != '') {
            if (required == true) {
                label = label + "*";
            }
            var container = '';
            if (type == "header" || type == "paragraph") {
                container = '<div class="col-md-12"><div class="form-group">' + item + '</div></div>';
            }
            else {
                container = '<div class="col-md-6"><div class="form-group"><label>' + label + '</label>' + item + '<label class="has-error"></label></div></div>';
            }
            $(form).append(container);
            item = '';
        }
    }
    

 

    $('.customSelect').select2();

    $(".autocompleteField").each(function () {
        var values = $(this).data("autocomplete");
        if (values != undefined) {
            var source = values.split(',');
            $(this).autocomplete({
                source: source
            });
        }
    })
}


function setFormData(clientData) {
    formData = clientData;
    for (var name in clientData) {
        var inputName = name.trim().split(' ').join('_');
        if ($('[name="' + inputName + '"]').length > 0) {
            var tagName = $('[name="' + inputName + '"]')[0].nodeName;
            if (tagName.trim().toLowerCase() == "input") {
                var type = $('[name="' + inputName + '"]').attr("type");
                if (type.trim().toLowerCase() == "checkbox") {
                    var stringArray = clientData[name].split(',');
                    stringArray.forEach(function (item, index) {
                        if (item != "") {
                            $('input[type=checkbox][value="' + item + '"]').prop('checked', true);
                        }
                    });
                }
                else if (type.trim().toLowerCase() == "radio") {
                    if (clientData[name] != "") {
                        $('input[type=radio][value="' + clientData[name] + '"]').prop('checked', true);
                    }
                }
                else if (type.trim().toLowerCase() == "date") {

                    $('[name="' + inputName + '"]').val(clientData[name]);
                }
                else if (type.trim().toLowerCase() == "time") {
                    $('[name="' + inputName + '"]').val(clientData[name]);

                }
                else {
                    $('[name="' + inputName + '"]').val(clientData[name]);
                }
            }
            else if (tagName.trim().toLowerCase() == "textarea") {
                $('[name="' + inputName + '"]').val(clientData[name]);
            }

            else if (tagName.trim().toLowerCase() == "select") {
                
                var stringArray = clientData[name].split(',');

                stringArray.forEach(function (item, index) {
                    if (item != "") {
                        $('[name="' + inputName + '"]').find("option[value='" + item + "']").prop("selected", "selected");
                    }
                });

                $('[name="' + inputName + '"]').select2();
            }
        }
    }
}


function getFormData() {
    var retStatus = true;
    var data = {};
    for (var i = 0; i < form_json.length; i++) {
        var type = form_json[i].type;
        var label = form_json[i].label;
        var regex = /(<([^>]+)>)/ig;
        label = label.replace(regex, "").replaceAll("&nbsp;", "").trim();
        var required = form_json[i].required != undefined ? form_json[i].required : false;
        var name = label.trim().split(' ').join('_');
        console.log(name);
        var value = "";
        if (type == "autocomplete" || type == "date" || type == "time" || type == "number" || type == "text") {
            if (type == "time") {
                value = $("input[name ='" + name + "']").val().trim();
            }
            else {
                value = $("input[name ='" + name + "']").val().trim();
            }
            if (required == true) {
                if (value == "") {
                    $("input[name ='" + name + "']").parent().find('.has-error').html("Required*");
                    retStatus = false;
                }
            }

        }

        else if (type == "textarea") {

            value = $("textarea[name ='" + name + "']").val().trim();
            if (required == true) {
                if (value == "") {
                    $("textarea[name ='" + name + "']").parent().find('.has-error').html("Required*");
                    retStatus = false;
                }
            }
        }


        else if (type == "radio-group") {

            value = $("input[name='" + name + "']:checked").length > 0 ? $("input[name='" + name + "']:checked").val() : "";
            if (required == true) {
                if (value == "") {
                    $("input[name ='" + name + "']").parents(".form-group").find('.has-error').html("Required*");
                    retStatus = false;
                }
            }
        }

        else if (type == "checkbox-group") {

            var check_value = [];
            $("input[name='" + name + "']:checked").each(function () {
                check_value.push(this.value);
            });
            value = check_value.join();

            if (required == true) {
                if (value == "") {
                    $("input[name ='" + name + "']").parents(".form-group").find('.has-error').html("Required*");
                    retStatus = false;
                }
            }
        }
        else if (type == "select" || type == "Currency" || type == "Source" || type == "Vertical" || type == "Country" || type == "State" || type == "City" || type == "UserList") {

            value = $("select[name='" + name + "']").val();
            if (Array.isArray(value)) {
                value = value.join();
            }
            if (required == true) {
                if (value == "") {
                    $("select[name ='" + name + "']").parents(".form-group").find('.has-error').html("Required*");
                    retStatus = false;
                }
            }
        }

        if (type != "header" && type != "paragraph") {

            data[label] = value;
        }

    }
    if (retStatus == true) {
        return data;
    }
    else {
        return false;
    }
}


function getDropDownValues(label,url,type)
{
    $.ajax({
        url: url,
        type: "post",
        dataType: "json",
        contentType: false,
        processData: false,
        success: function (result) {


            var options = "<option  value=''>select</option>";
            for (var j = 0; j < result.length; j++) {
                if (type == "Currency") {
                    options += '<option  value="' + result[j].CurrencyName + '">' + result[j].CurrencyName + '</option>';
                }
                else if (type == "Country") {
                    options += '<option  value="' + result[j].CountryName + '">' + result[j].CountryName + '</option>';
                }
                else if (type == "State") {
                    options += '<option  value="' + result[j].StateName + '">' + result[j].StateName + '</option>';
                }
                else if (type == "City") {
                    options += '<option  value="' + result[j].CityName + '">' + result[j].CityName + '</option>';
                }
                else if (type == "UserList") {
                    options += '<option  value="' + result[j].UserName + '">' + result[j].UserName + '</option>';
                }
                else {
                    options += '<option  value="' + result[j].Name + '">' + result[j].Name + '</option>';
                }
            }

            var inputName = label.trim().split(' ').join('_');

            $("select[name='" + inputName+"']").html(options);
            


            
            if (formData != []) {
               
                if (formData[label] != undefined) {
                    var stringArray = formData[label].split(',');
                    stringArray.forEach(function (item, index) {
                        if (item != "") {


                            $('[name="' + inputName + '"]').find("option[value='" + item + "']").prop("selected", "selected");
                        }
                    });
                }
            }

        },
        error: function (xhr) {
            if (xhr.status === 401) {
                window.location.reload();
                return;
            }
            toastr["error"]("Something went wrong. Please try after some time.");
        }
    });

}