using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;

namespace SUBIR_LAUDOS
{
    /// Credenciales de Firebase quemadas en el codigo, una variante por clinica.
    /// Se selecciona en tiempo de compilacion con /p:DefineConstants=CLINIC_XXX,
    /// de modo que cada clinica recibe un .exe independiente y autocontenido,
    /// sin archivos de configuracion externos.
    public static class FirebaseConfigProvider
    {
#if CLINIC_NEUROISBE
        private const string ServiceAccountJson = @"{
          ""type"": ""service_account"",
          ""project_id"": ""neuroisbe"",
          ""private_key_id"": ""fddb9dfe2e7af73a2861a187c03149617f88dee7"",
          ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvwIBADANBgkqhkiG9w0BAQEFAASCBKkwggSlAgEAAoIBAQDVpL/uG23TEQfL\nJLRcYX+ufbFEr8UCpnNQDjvV/8+wsim4h3nRUBWRy410vmw00ZHmSNvU9KAxiHJV\nCR4pqSqOgCZs45NlkXAa9zSgM3B9sYi3iqk6/TmQlrq/qZi/ryzrtOeya0Zn+fUS\npW4H8kOZoPkLuCXxWLEmWRsbrQ4bO6U3hgeAFu3CAlr9KFPBXFeyt8b3fiJCdVj8\ngK2SiNEJbGYWcmpO1UC+j3l0eaJT4IKZLyq9WYB040V5qBXVCC/gNdjcLlZ7Obx6\nX4e5vAVVpfEnCpPFMjFAhhUGG3CJ/k4+w3+gweO8SwLMToxMJd8PSLrJbee+mhzz\nGRwLsf8/AgMBAAECggEAGmEJQcEpQlJr/+08R9vSBB2I8c4yKS2cN1pKkRXQ8yRM\nenhf1jRpNWNIyA1rFup5dVGxsw2xaexLEazaiJJWqtmv5OoEnRnkGbBEUzOGxD5T\nfzYjxyDVJsE1tcyfC6v5g/EGWsVcICKA3BiJCXokVqfFmGjYZoBo/y8pZbVsdHgj\nFEnR07i0ugdDNlGzjNzF7L5kawZP7K4Od/twyjf/P83nMqbeJgEtLZTYKs2NlHTI\nQZrPNXBMEfXAuyIkyt+XeqQt74KUr2QRvVYVAdgdPms38INIkA5aawEAM/4OPkrn\n+NKsJJVE6EO9xl5PqyuZqqZCazRvsqCTsMgSv+8nIQKBgQD0AuBdhxPCStSyO6b9\nOCMdamzOxp7C4aE4qguSx0EFpReSLfeoWkN+TDdA8+L4srS/mVcBjd4l5atdBCK6\nzhJT1EyLIw94s3dCddwcunw2k/kHVvVn9a/DBCsqKpLRzKERCrEy0PSHiT7lk1rE\nPjAfQygt9dXH1zaAQI+vMhhjWwKBgQDgI+ovLPEvrnqPJNBejcTYSe2K8B8vMlLz\ndfTDjWALbgnx4bURxwjdL9g6icWZPeKYqG54ZQahu5PyjfrKm4MCUaX2q5Be64xH\nm71th8FrFfCKR7EqsUyyhuiLyoFWF43jHLQexeMUJZzxf29Z6er3Z+fzaHJy8mPK\nt3rCxg1M7QKBgQCfJpUiS2zmx5ns2h1zgT7d+8EWKNP59eIKrFY6GL3fKauzC0pB\nwwXMhXdwZOIAJcbgROpLuDVRcHgRhhYE001+4bQ+99IqfptlfKvhDPzhOCgv0lbj\nxIor3zcsHHKAZkATdm7W3xTupeShJjgIUStf6JR3TaVu337LrdBJi5n+iwKBgQC2\nkAo7CpwYfkENPqsJmOdwVCbLN/Hue0rdSoJmlUxZgvNOtMzLAhbSMhoo8/aibqmW\nNfpkzcStDx/ePI69YBVBWkeXtv4MkkbcPJn6EM0V7/TQbLx9TZRvBTt8QSE/gkfr\naIG9Xukqi8hdW7LSxZjAkz12IOi3f36Qqwmug6ppsQKBgQCYK4MrxiO6POcJ4VmW\nO8/mC4hiEQg8zUQSOKVSXSvLNHt2lVCakGUsAml7+CKmFeFFcEvj7c1AmS6fqiju\ndvv7mLdLezjT6Vo4xCuqzUGJoSqCB9KFMHqqq148F3yrakDOAMB0uo9U5GilTCCa\n7D6pS5Qiaqmm+/HVBDkNUJo6pA==\n-----END PRIVATE KEY-----\n"",
          ""client_email"": ""firebase-adminsdk-fbsvc@neuroisbe.iam.gserviceaccount.com"",
          ""client_id"": ""117523555434336403284"",
          ""auth_uri"": ""https://accounts.google.com/o/oauth2/auth"",
          ""token_uri"": ""https://oauth2.googleapis.com/token"",
          ""auth_provider_x509_cert_url"": ""https://www.googleapis.com/oauth2/v1/certs"",
          ""client_x509_cert_url"": ""https://www.googleapis.com/robot/v1/metadata/x509/firebase-adminsdk-fbsvc%40neuroisbe.iam.gserviceaccount.com"",
          ""universe_domain"": ""googleapis.com""
        }";
        private const string BucketNameValue = "neuroisbe.firebasestorage.app";
        private const string WebApiKeyValue = "AIzaSyAaxkIf3gpEEusjmC_MC4SohpSqP1h5m9E";
#elif CLINIC_MBLAUDOS
        private const string ServiceAccountJson = @"{
          ""type"": ""service_account"",
          ""project_id"": ""mb-laudos-new"",
          ""private_key_id"": ""46ad914ba539ae85d9d7900cc1b0623c9df39643"",
          ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvgIBADANBgkqhkiG9w0BAQEFAASCBKgwggSkAgEAAoIBAQDgV7Gh63JJn+o0\n5gcOKW0bFxkAsxl4KHEvJA9VFTRML1m5PK6lb+j6UUFyZZ/pYxH8fkT3cTZ5VVAv\nVZ5n4G6XSCsLv3nd61kgyPCnyXf1K++KilZf+Maynf1K0djRWPsX9I0x301f8Bh4\nVAu1yaQtayTPtDp5aKMvDbLhCzMBt9GWEoi/rR2mJIwqnLlDlw06K7e5RDzfHlFQ\nBPUK4V9KC/Aw3/a3WpaD/wGd0CEK1YhgikVUE7dk567bId8IDHAwFJZE7ILmmRGL\nQzH5mRlWR5ABaii2RnG6KrXBo4duFseVKHUFb+UFlIsF5Kxz6+BXp/X6CgUoatWq\n/MT1SCVtAgMBAAECggEACe0+jbMRQP3aztUTvNfnwMod2o0SO4yL5nUYy7HGKvhj\nLdzLo1IpI7e2Rt8+TPbhKWtWQTp44LP+CDTTGeFcFSh7Hj2gL2ZtG0zTjbAyX96F\nQ+2Fj1nNCsNjjwzA65/WbyOzntIYWEVo5uPq7oIxEQD56QLlj3tGmMaFnzWapvYr\nu16bmYe65AjLSIvWddeWbFOXlfjAY5KY/BzS9Yc9Ezlv40oZcKQODEzJ3at+5BAV\ncyzY/szBUc1zp5wOwBoKdlI4VKG2cq5aQn1OE1aQbwTeq58o7aopeuGeS/1xfnDB\nGMhUVjtW49kfIz4ATJ4p9+t2GaSE1c7mTJYLtdbjlQKBgQD1f6pZllfRarcI78v8\n/3sD6xAplYmMzK+FWmM/IwREP3UlhpH1HTaCveb4cCJf15i4NAvJSj529faiy+Ob\nqYcDhllbFtZQETGjo75uRzigcoi1n/Q7abX2bu3CGqJGylBQSF9rkWThcKhMnXhs\nEqcZ5lUBVCjtHT5EDTK/lhGx5wKBgQDp8FupPU3iZ/fMbCSZoUd0xaVMV2RRn7NN\nHjU9DLy2ddKdjyAqBwsrtJR5rycHwS7ZZpC7xJXTxW+q93Fp6d+qK+cT7bAmibAW\nnrUA2NHm2owovTUj6Q5OVhj6GhXJ5RH3S/QCMbwSYGBDefLg6kG7Umhx6rY8fmRh\nmT8kMQdriwKBgE22rixR5VbLm0le74oVLdHdtW4Ugkhp+x4RsN0pro4UMHdClC2t\no7Xbe6Qlixwf2Z5mC10a/Y8W6Y47UL/T+INrIhotroYGC1qr2Pp73TcdSp2EFwI/\nwnRSRT1uxPP301i2sE4S5oZe7UfjiV1cwjz2pu4WwCXfXfiY3Pm8/bj9AoGBANIr\nTE4Jc3VaLneLGH6lNEsmXdDuGoRyU2WPJAlK7ieGRseilCTt2w1S2KlRwGDpH6vU\nx2bJwElXcXFJiKy8nmKFur5epgiZXoeT4c12/WzHH3BiO+GdOWsLUrkuwjB2CeQA\naqGmCO8BgrpcTuXdz1v5NzhQw5QpgQll4iIjoiTtAoGBALgL6Yxi4lpoRo6tjTsQ\nbaqn3z1x79DumVdjY2Hah7awcQOl8uKJ3FG6TvSu9i3FydhFQ1umchunvJZJXm6N\neKeug4AzlYY/aNEE4AVyhhSLEqDTn9iYpJSEOMSHjM8dSk4jN56a2UxT7RPh995a\nhktLxLOzqcih/6AeR+v1dmVM\n-----END PRIVATE KEY-----\n"",
          ""client_email"": ""firebase-adminsdk-fbsvc@mb-laudos-new.iam.gserviceaccount.com"",
          ""client_id"": ""105973862601503077910"",
          ""auth_uri"": ""https://accounts.google.com/o/oauth2/auth"",
          ""token_uri"": ""https://oauth2.googleapis.com/token"",
          ""auth_provider_x509_cert_url"": ""https://www.googleapis.com/oauth2/v1/certs"",
          ""client_x509_cert_url"": ""https://www.googleapis.com/robot/v1/metadata/x509/firebase-adminsdk-fbsvc%40mb-laudos-new.iam.gserviceaccount.com"",
          ""universe_domain"": ""googleapis.com""
        }";
        private const string BucketNameValue = "mb-laudos-new.firebasestorage.app";
        private const string WebApiKeyValue = "AIzaSyAu1z7gYHrwWedZBF3Jac_82crEuIpQTOs";
#elif CLINIC_NEUROMA
        private const string ServiceAccountJson = @"{
          ""type"": ""service_account"",
          ""project_id"": ""neuroma"",
          ""private_key_id"": ""c2e66db8db3aec2ea52ccc64d416199b263d707f"",
          ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQDRnKxDD8y17OTU\n9AyoRmXMhY66yALVv9FfU4UgmM9MqSowSZOJNkuLOYfc5oq7DHGvsFh3x1OQqJsp\nInS4dm5LYjNHPBguRMFra7BoAEj98qOcpmypID/Kd2J6ExWbGhtprOWfvDsr/thU\nx9kymWskVTIQB5Mp9zuDNY5ZBxFYWZvTtnFbaYqEo+qE00kULGDeT9qgpRjk+53f\n16pgq95qSk0SJoWx5Vu8exbFGBx2CuQN7ecL0OEvmU8ZExiKtAVnlKXgvbXEqY9G\nTmpx+O5+YVKsiZdaXfNOLIN29q9fG1XQh3ZyMc9SOnHSWmjXoh+B4nmYxgnPiBg+\nRwP0P6TFAgMBAAECggEAVtBDzDaT+1kU4Vn+kAcwDEfYeGV0PyEFzyxhO8HuQXri\nnUMr1q1lFlGKgqP9G0EpKLGpwloMsyIRuTSrEOcEATa3tC4gebFCRoJAeqJ7mKnQ\nt4V6BYX0xZ8yawrSbP2gEuFn7QNhonQXFu36d+lwpYifhmIMwlnCDTK2NQsnVOZv\nUQ55XcrLqW/Qa3mLIRLUGL5xtXfb86iE3a1s3CqR/KKczywMElnV0MPtiJmYP0JM\neSmti7P94VVyXArmXY4vScdgy7y/UbNF0ruXlqa0sJJQ8gkyiVHDcd6lexNy+b/d\n/Gy33aeDoDOZVGqI+kqAr9dk0IPWK8ev7bRuxzXzdQKBgQD+0kGycZaVm5npfeIE\nUV1c/2vebr4NqFarraH88NYSciYlvtqmYIgwgyFQe963huVKMqauMDOrmAcYgU2D\niLFRS+NadZ0ZHFEMYFoKrj0ucBz+YRlNYbF/bHvUn8f2/fHSH2K/oEPUS/kH0inV\nlHzVn7bxCaLo3qyJ8sC+TnwVRwKBgQDSlOHa6b8/+6vZtFAsISI/K7SMuXmzQTRp\n3vbZWC+tg1EP9yupTyOUDyp2k0BFc/6HWPiEzATKUwA3UIE1hM1EFxpAry4gdYEU\nsNd7dnLcMmFTi9hesm8ozPfebNyNYRtoR/wSKS/A30+ExGxlTdiNy/LYAHNugmWb\nnjnmgW+rkwKBgEP9OYYxBGqaf7Bq4/ke9Hgxtkg85/yg468evs/MOnHlfwQnLhOi\nQfQfqK3evwfcuCTZ6tsjBUZNY+dH6LSlrhnw05J5OxdOFNnmg1/CKZTQWQwOQEAD\nRuamvUt37lSaYQEdWq2iRzbHpoRNsNfJrJ0a5ibd2Vekwgh0erTMIBNVAoGAUT+M\nXPBvD/rEdXzyqfQmyITOZrVxVU5FMMwMJhO2YZYXArf1KqAUNB4d3h42YBW/EO2t\nBV/KQV4A6VawY7vXjvvy7x4oB/IOWbNZkJNFAdyWXKvKUc86wF1FDZanCg17i6Kq\niT9G433Fqo423GdKtHsKOXkDEJJTLdXAtUUflu0CgYEAlBfUwYLpXiCbshzlwEVe\nxO1PQDqKwwLLNAKCqssvfugJD3gzSGd7xP1Mu2IR6CL36nl+uuBzwBvVEodmu5xa\nlFHh1Ck7evLcSg6lQH84aGe6CGo4hHQRxcs38LCtivDUnfvTlL2smzjTN41qPXtf\ntCR3fNNBSuQPjbv8UQ2PEs0=\n-----END PRIVATE KEY-----\n"",
          ""client_email"": ""firebase-adminsdk-fbsvc@neuroma.iam.gserviceaccount.com"",
          ""client_id"": ""105172881533586456588"",
          ""auth_uri"": ""https://accounts.google.com/o/oauth2/auth"",
          ""token_uri"": ""https://oauth2.googleapis.com/token"",
          ""auth_provider_x509_cert_url"": ""https://www.googleapis.com/oauth2/v1/certs"",
          ""client_x509_cert_url"": ""https://www.googleapis.com/robot/v1/metadata/x509/firebase-adminsdk-fbsvc%40neuroma.iam.gserviceaccount.com"",
          ""universe_domain"": ""googleapis.com""
        }";
        private const string BucketNameValue = "neuroma.firebasestorage.app";
        private const string WebApiKeyValue = "AIzaSyDkS-CU_CNVhjAR4zPaWzUXbNsOSOH0vr4";
#elif CLINIC_NEUROSMART
        private const string ServiceAccountJson = @"{
          ""type"": ""service_account"",
          ""project_id"": ""neurosmart-638df"",
          ""private_key_id"": ""970dd3c8626f9c3696122affb551ed28c0ba002d"",
          ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvgIBADANBgkqhkiG9w0BAQEFAASCBKgwggSkAgEAAoIBAQC2xy0oFrpMpOxc\nB5DD2/otElMeKNtEUI4BhZK97p+LdRA+MiJzLzPQGVs5+8PqkUPgsROgWQsSper5\nr5bAbW6EOnCPPZ5hTQSVX8NFFAY1rh56RMTzdGShSolp5rtfMLrATwL6vvZAOhG6\nYk9nIUFf+FqxtoSmt4V8O1VEmKwUFmFkdElfzV8MyUTKHTb93pYcVJtvaWtcGSMC\n3eM4kK7zhEJcCvm0FZdFaxOfmnZnOJVR+Z6HfpjbQiCmB805u1HZG/KiK2f6ee8/\nzFZ0gxCjmNd1XLBqQVVtRIzeUN/8jthjjPSjzZWAuJmSZ9iJUB+DXeCSIBVRkCOo\naBEP+e8PAgMBAAECggEAU615B27sSJWCnhlalchaTxMiGV8kDzD/6kNwLGMYCL0F\nvCuwqOIVyvIo2TFhfryVgkMfVJwfXSC3pCrWje8rlv64NGPF5A7iB87JM5FYzG+U\nBW8BaeHCBjN9GI4o/wnsnYkuuIP/ceUD47wJVRIc/2ZQgyansTm4s2jofxiUQzc7\nW4JR7eH7yh2dV0P/4ND/T3w3FiNMufzhLW+0j20qQt7i4t7mJkIFV6Lv0cjPfJbH\nGT+rLGHpZPjEvbdZzWlVCp+hOsU5PV9IgjG6MQhX9/4Y9UWzHTSur7S26EfO0H7C\n+RauLO7Zmg1Op5pDh3plVy26Mmm3Orbd2aQf+gCCkQKBgQDmFLjs3fLLZgX+Qcx4\n36mynVoFjvwPWGg0dxB5itwidcuq2+2J5Gk1Z33YjI4KDlnlYmMfDcHzlx3HbOxy\nDFJstdMX5IdNpBYJpRCrrp5jBjsc1D/HntNQk7Y7UrsqvndH4iDPHOQtqoyG+llg\nCzgSIMrMFP7hiWqqL72j8UAnHwKBgQDLXkpx5n09c99bFoEAFUQJZ8QzIQA6S+L4\n+nwhKCRz/GUpEG/ic0vrSZKSHpMZf77GUxOxkG6j/ME5/q5O9yJn0uIGIxl1+VUD\nZBk3c7WhgAxnSV1x1VVRmWKTmBh7eMXGFNWXWx+h8VKlRAA6pNKn87WCUwpY4YrF\nFbmWU2vqEQKBgQDUgaFHzbu517KDY1yq69H+Ek2aQrVWqw4cHziNOg8WmPwTBGzC\nZsAxvjPC9hce/KBVOGlavkc8aH/tuRIuSGk81TdyovXBZWOhZt8d4vuRdKjWeMer\n5WtByhyPcFtFIIRlVVt+UC4Ea7i91q8EAXi5baZBlsbPoy9snwmmSWY6ewKBgC+m\nvFLL6vSHPgKd10Qpt3NsuPAx/1epiFlGd+dc/I2gyiNBErZAxb0v1AQg3d7Pq+fU\nd3zXltUd2Di6kCU4ivtA0m0VtFWMQns07SOtHRXmZwGckySlFAS2p/5lWPc1aUHs\nh8+bLmJHpVHMCTG0hReNZy5OPtJsppNfb8jlaxfBAoGBANNAU6/q2rQ6QqC4hvb5\ni4LgYaOMXac9lmLwR/wC7SXjDOnbLI5DnisRMCbixHhkDOVMG7SZ+8d5pO6XpACX\nDmAIL2vXtoEmqZcaBr/5ujRrGeaTcADOJhsMnSKZngejmINSXPZvgbhmiFV18uP4\n19ZfU6LmeSkobcW+GeaUrEBy\n-----END PRIVATE KEY-----\n"",
          ""client_email"": ""firebase-adminsdk-fbsvc@neurosmart-638df.iam.gserviceaccount.com"",
          ""client_id"": ""112054853518872731238"",
          ""auth_uri"": ""https://accounts.google.com/o/oauth2/auth"",
          ""token_uri"": ""https://oauth2.googleapis.com/token"",
          ""auth_provider_x509_cert_url"": ""https://www.googleapis.com/oauth2/v1/certs"",
          ""client_x509_cert_url"": ""https://www.googleapis.com/robot/v1/metadata/x509/firebase-adminsdk-fbsvc%40neurosmart-638df.iam.gserviceaccount.com"",
          ""universe_domain"": ""googleapis.com""
        }";
        private const string BucketNameValue = "neurosmart-638df.firebasestorage.app";
        private const string WebApiKeyValue = "AIzaSyBXGCMxjr9sZEh57ZPHLhUwdrCljEyFKBg";
#elif CLINIC_NEUROSP
        private const string ServiceAccountJson = @"{
          ""type"": ""service_account"",
          ""project_id"": ""sistemalaudos-d4460"",
          ""private_key_id"": ""832456cea45d8e53aa3f5aa2ca506e18ae69b23c"",
          ""private_key"": ""-----BEGIN PRIVATE KEY-----\nMIIEvgIBADANBgkqhkiG9w0BAQEFAASCBKgwggSkAgEAAoIBAQDmKjPb3vrjmtMq\nIxB3wI5Yq9DPvaxyopqrqebyMNGWOBURhkdJvzSwtbpex10Bp8gQ6NhkaSJw7c0U\nVJsdABUEK1ng+Y4XMUlV3FfXI1HfxLZDajgY247lPptK5A22SLaduwlzVTrDnhgU\neqopXuGNA3G/q/tSee7/7F+AD7kWsDweHhh+IpYQg/Ij/xsSW1jT2nHvG1Eapfsd\nvkvAKF6XndISxiuWqdJfRbRfQevibaGhLV73VA0WFSrteADsL3TpDtpQzAaAXOla\n6bz6DO9JedhUjKkJn3BtuIsqS0Oqmzs6EKFq0b0GXQzbPG5SY4nnM6Bp9fXx2V1f\nerpfWi5LAgMBAAECggEANVuJRCqQLR2iYH1afviDx2ilctN82+J4St2LbZAFtnZv\n4+0mL6GE/IZUm05KcGzOA6WHLNf2pQlr5o+qmfF/7cSDBJW17AiAAMihEH3eqCp5\nOm2wbYrQuLJn29e8mgqHU0+d5D/Y7KqE2JKLSiX10fP/dbjP/ZHI50mL5is+9FQc\nHunMJUNBXCMBK+VL3t5fpnyj+NgqYVLlbL9vonlA/3U4WzNgcYJcbngSA2lgisMR\npyCEALtzBjFHDULSsJAidFT6kTllDipHbGuHmNRHQHswuZeN0VknUah+o2w3G5bw\na1bGiAVfeoYJ1ETIgUN/Vr+rehZoE7nMULZUnAoJQQKBgQD+m96+AHrM507YgUJw\n+c3XDgQU+m5jt25cpRoxbts+Mluk2tXr1TuFue/XolZ4Gqwn1kynF/SK6DiNclHD\ncBH7+5I1+NETmhINvB7y34Hgg5E+JMW4mQWkIIvf6/naJPYoM2xSEFO91ZdEVTsT\nthUXxnqzjs6T0FJEa8VpOjdH6wKBgQDnbCRO9urJhmosCZSmYttG88gzlMfVLtON\nSlcGa16xaQvJ1LbQWKDEB636msrMSlCorq9lgZiQ9mdeo4plh8uH+81N0PIy9A2Z\nRUUEolJOVbb52NO8+2TCof/2Ezfxb7ScGEwWFY+dBmLvoHdS2900XnF6XYXxJoAj\nRbj3zQR7IQKBgQDkIgHJOWDO7IsnT1qbJBmeEj7yFRqIWrmWZZE8rdngtvqKklKP\nh3ZX8izHh/v2jd+nqkrwhXRmaoERrFc6yNY0dEuj9JhR+gEnMWKBuGcFJp4jkotf\nRi1ZzJfIQgaTwf6WMs1iEqMWO6XYYo4WsVXhAcS70r+ijkzIZdBy4ujZlQKBgQCq\nVxg2o1rYcT7PIVIwUo2SoTgYd4fLrAb9dd2ulPODZI3Pxum1W7ch84Ek+DETxBOw\nxbvG3GhfM2+M4pWo/BZdBoPspkLQLIGh8rHFonEwxbjEGMxpyyU0eie8ihLgfNeV\nGfFPRBmMfDnwpc2OyNT+ihG+/v3rLeqdi+GFTHvi4QKBgEOecWO4YiiNqInGfThQ\nHfBdbUg/T/3OODs1521HVUl2ggMEEfkVussxQ0uVKqyabo7LgHZNnvGaxAIZoByy\npeFwb5cXNq6l9McKB/XMEz5k+2Yr/qHbecxLGpfbPWLJRMVxZQ6R4enROIkYRDOr\nU4HyRzyQecvt7nanHNMax06t\n-----END PRIVATE KEY-----\n"",
          ""client_email"": ""firebase-adminsdk-bsnfv@sistemalaudos-d4460.iam.gserviceaccount.com"",
          ""client_id"": ""106423701024687173031"",
          ""auth_uri"": ""https://accounts.google.com/o/oauth2/auth"",
          ""token_uri"": ""https://oauth2.googleapis.com/token"",
          ""auth_provider_x509_cert_url"": ""https://www.googleapis.com/oauth2/v1/certs"",
          ""client_x509_cert_url"": ""https://www.googleapis.com/robot/v1/metadata/x509/firebase-adminsdk-bsnfv%40sistemalaudos-d4460.iam.gserviceaccount.com"",
          ""universe_domain"": ""googleapis.com""
        }";
        private const string BucketNameValue = "sistemalaudos-d4460.appspot.com";
        private const string WebApiKeyValue = "AIzaSyAsoXFRhg50hPNgx9DIAE4NuCYdoUGEVbc";
#else
#error Debes definir una constante de clinica al compilar: CLINIC_NEUROISBE, CLINIC_MBLAUDOS, CLINIC_NEUROMA, CLINIC_NEUROSMART o CLINIC_NEUROSP (por ejemplo, /p:DefineConstants=CLINIC_NEUROISBE)
#endif

        public static string ProjectId => JsonConvert.DeserializeObject<dynamic>(ServiceAccountJson)["project_id"].ToString();

        public static GoogleCredential Credential => GoogleCredential.FromJson(ServiceAccountJson);

        public static string BucketName => BucketNameValue;

        public static string WebApiKey => WebApiKeyValue;
    }
}
